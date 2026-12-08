class Solution {
    public long maxPrefixMexSum(int[] arr) {
        Set<Integer> present = new HashSet<>();
        for (int v : arr) present.add(v);
        long k = 0;
        while (present.contains((int) k)) k++;
        long n = arr.length;
        return k * (k + 1) / 2 + (n - k) * k;
    }
}
