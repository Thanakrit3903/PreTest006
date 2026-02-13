CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    product_code VARCHAR(19) NOT NULL, -- รวมขีด (-) เป็น 19 ตัว
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);