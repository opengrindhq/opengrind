package com.example.depot.repository;

import java.util.Collection;
import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.OrderLine;

public interface OrderLineRepository extends JpaRepository<OrderLine, Long> {

    /** The lines of many orders at once, each with its product, in line order. */
    @Query("select l from OrderLine l join fetch l.product where l.order.id in :orderIds order by l.id")
    List<OrderLine> findWithProductByOrderIds(Collection<Long> orderIds);
}
