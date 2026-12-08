SELECT o.sold_on, o.bouquet, o.price FROM florist_online o JOIN florist_counter c ON c.sold_on = o.sold_on AND c.bouquet = o.bouquet AND c.price = o.price;
