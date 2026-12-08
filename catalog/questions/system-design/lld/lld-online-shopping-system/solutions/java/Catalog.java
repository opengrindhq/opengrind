import java.util.LinkedHashMap;
import java.util.Map;

/** The products and their shelf stock. Reserving checks every line before it takes any unit. */
class Catalog {
    private final Map<String, Product> products = new LinkedHashMap<>();

    boolean add(String sku, long price, int stock) {
        if (sku.isEmpty() || price <= 0 || stock < 0 || products.containsKey(sku)) return false;
        products.put(sku, new Product(sku, price, stock));
        return true;
    }

    Product find(String sku) {
        return products.get(sku);
    }

    boolean restock(String sku, int qty) {
        Product product = products.get(sku);
        if (product == null || qty <= 0) return false;
        product.stock += qty;
        return true;
    }

    boolean setPrice(String sku, long price) {
        Product product = products.get(sku);
        if (product == null || price <= 0) return false;
        product.price = price;
        return true;
    }

    int stockOf(String sku) {
        Product product = products.get(sku);
        return product == null ? 0 : product.stock;
    }

    boolean reserve(Map<String, Integer> lines) {
        for (Map.Entry<String, Integer> line : lines.entrySet()) {
            Product product = products.get(line.getKey());
            if (product == null || product.stock < line.getValue()) return false;
        }
        for (Map.Entry<String, Integer> line : lines.entrySet()) {
            products.get(line.getKey()).stock -= line.getValue();
        }
        return true;
    }

    void release(Map<String, Integer> lines) {
        for (Map.Entry<String, Integer> line : lines.entrySet()) {
            products.get(line.getKey()).stock += line.getValue();
        }
    }
}
