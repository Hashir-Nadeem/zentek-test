# Architecture Diagram

This is a simple event-driven view of how the Products API could sit inside a distributed system.

```mermaid
flowchart LR
    UI[React Products UI] --> GW[API Gateway / Ingress]
    GW --> AUTH[Auth / API Key Validation]
    AUTH --> PRODUCTS[Products API]
    PRODUCTS --> DB[(Products Store)]
    PRODUCTS --> BROKER[(Message Broker)]
    BROKER --> ORDERS[Orders Service]
    ORDERS --> ORDERDB[(Orders Store)]
    ORDERS --> BROKER
    BROKER --> PAYMENTS[Payments Service]
    PAYMENTS --> PAYMENTDB[(Payments Store)]
    PAYMENTS --> BROKER
    BROKER --> NOTIFY[Notifications Service]
```

A real deployment would usually keep Products, Orders and Payments in separate services with their own storage. Product changes could publish events like `ProductCreated` or `ProductUpdated` to a broker such as RabbitMQ, Kafka, Azure Service Bus or AWS SNS/SQS. Orders and Notifications can subscribe without needing tight coupling to the Products API.
