package com.example.depot.repository;

import java.util.Collection;
import java.util.List;
import java.util.Optional;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Stock;

public interface StockRepository extends JpaRepository<Stock, Long> {

    /** The product's shelves in pick order (by location code). */
    @Query("select s from Stock s join fetch s.location l where s.product.id = :productId order by l.code")
    List<Stock> findShelves(Long productId);

    Optional<Stock> findByProductIdAndLocationId(Long productId, Long locationId);

    /** How many of a product can still be sold: what is on the shelves less what is held for orders. */
    @Query("select coalesce(sum(s.onHand - s.reserved), 0) from Stock s where s.product.id = :productId")
    long availableFor(Long productId);

    interface Availability {
        Long getProductId();

        long getAvailable();
    }

    /** {@link #availableFor} for many products in one query. A product with no shelf is left out. */
    @Query("select s.product.id as productId, sum(s.onHand - s.reserved) as available from Stock s "
            + "where s.product.id in :productIds group by s.product.id")
    List<Availability> availableForAll(Collection<Long> productIds);

    /** Every shelf, or one product's, with the product and the location, by SKU and then location. */
    @Query("select s from Stock s join fetch s.product p join fetch s.location l "
            + "where (:productId is null or p.id = :productId) order by p.sku, l.code")
    List<Stock> findListing(Long productId);

    interface LowStock {
        Long getProductId();

        String getSku();

        String getName();

        long getAvailable();
    }

    /** Products whose stock that can still be sold is at or below the threshold, by SKU. */
    @Query("select p.id as productId, p.sku as sku, p.name as name, "
            + "coalesce(sum(s.onHand - s.reserved), 0) as available "
            + "from Product p left join Stock s on s.product = p "
            + "group by p.id, p.sku, p.name "
            + "having coalesce(sum(s.onHand - s.reserved), 0) <= :threshold order by p.sku")
    List<LowStock> findLowStock(long threshold);
}
