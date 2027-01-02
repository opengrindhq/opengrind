class Solution {
    public int greatestProductPair(int[] arr) {
        Set<Long> values = new HashSet<>();
        for (int v : arr) values.add((long) v);
        long best = -1;
        for (int i = 0; i < arr.length - 1; i++) {
            for (int j = i + 1; j < arr.length; j++) {
                long product = (long) arr[i] * arr[j];  // can pass the 32-bit limit
                if (product > best && values.contains(product)) best = product;
            }
        }
        return (int) best;
    }
}
