class Solution {
    public String abbreviateProduct(int left, int right) {
        int twos = 0, fives = 0, power = 0;
        double mantissa = 1.0;
        for (int k = left; k <= right; k++) {
            int x = k;
            while (x % 2 == 0) {
                x /= 2;
                twos++;
            }
            while (x % 5 == 0) {
                x /= 5;
                fives++;
            }
            mantissa *= k;
            while (mantissa >= 10.0) {
                mantissa /= 10.0;
                power++;
            }
        }
        int zeros = Math.min(twos, fives);
        int digits = power + 1 - zeros;
        if (digits <= 10) {
            long rest = 1;
            for (int k = left; k <= right; k++) {
                int x = k;
                while (x % 2 == 0) x /= 2;
                while (x % 5 == 0) x /= 5;
                rest *= x;
            }
            for (int i = 0; i < twos - zeros; i++) rest *= 2;
            for (int i = 0; i < fives - zeros; i++) rest *= 5;
            return rest + "e" + zeros;
        }
        String firstFive = String.valueOf((long) (mantissa * 10000 + 1e-6));
        long tail = 1;
        for (int k = left; k <= right; k++) {
            int x = k;
            while (x % 2 == 0) x /= 2;
            while (x % 5 == 0) x /= 5;
            tail = tail * x % 100000;
        }
        for (int i = 0; i < twos - zeros; i++) tail = tail * 2 % 100000;
        for (int i = 0; i < fives - zeros; i++) tail = tail * 5 % 100000;
        String lastFive = String.format("%05d", tail);
        return firstFive + "..." + lastFive + "e" + zeros;
    }
}
