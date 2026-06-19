pipeline {
    agent any

    environment {
        PROJECT_NAME = "DotNetDemo"
        BUCKET_NAME = "my-dotnet-artifacts"
    }

    stages {

        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Restore') {
            steps {
                sh 'dotnet restore'
            }
        }

        stage('Build') {
            steps {
                sh 'dotnet build --configuration Release'
            }
        }

        stage('Test') {
            steps {
                sh 'dotnet test --configuration Release'
            }
        }

        stage('Publish') {
            steps {
                sh '''
                dotnet publish src/DotNetDemo/DotNetDemo.csproj \
                -c Release \
                -o publish
                '''
            }
        }

        stage('Archive') {
            steps {
                sh '''
                zip -r DotNetDemo.zip publish
                '''
            }
        }

        stage('Upload to Storage Bucket') {
            steps {
                sh '''
                gsutil cp DotNetDemo.zip gs://${BUCKET_NAME}/
                '''
            }
        }
    }

    post {
        success {
            echo 'Pipeline completed successfully'
        }

        failure {
            echo 'Pipeline failed'
        }
    }
}
