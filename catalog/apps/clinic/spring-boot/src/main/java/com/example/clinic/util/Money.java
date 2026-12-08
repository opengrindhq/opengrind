package com.example.clinic.util;

import java.math.BigDecimal;
import java.math.RoundingMode;

/**
 * Money is a BigDecimal with two decimal places. Every computed amount goes through here so
 * that the rounding rule lives in one place: half up, to the cent.
 */
public final class Money {

    public static final BigDecimal ZERO = BigDecimal.ZERO.setScale(2);
    private static final BigDecimal HUNDRED = BigDecimal.valueOf(100);

    private Money() {
    }

    public static BigDecimal of(BigDecimal amount) {
        return amount == null ? ZERO : amount.setScale(2, RoundingMode.HALF_UP);
    }

    public static BigDecimal of(String amount) {
        return of(new BigDecimal(amount));
    }

    public static BigDecimal times(BigDecimal unitPrice, int quantity) {
        return of(unitPrice.multiply(BigDecimal.valueOf(quantity)));
    }

    /** {@code percent}% of {@code amount}, rounded to the cent. */
    public static BigDecimal percentOf(BigDecimal amount, int percent) {
        if (percent == 0) {
            return ZERO;
        }
        return amount.multiply(BigDecimal.valueOf(percent)).divide(HUNDRED, 2, RoundingMode.HALF_UP);
    }

    public static BigDecimal sum(Iterable<BigDecimal> amounts) {
        BigDecimal total = ZERO;
        for (BigDecimal amount : amounts) {
            total = total.add(amount);
        }
        return of(total);
    }

    public static boolean isNegative(BigDecimal amount) {
        return amount.signum() < 0;
    }
}
