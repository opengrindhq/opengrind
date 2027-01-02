class Solution {
    public long maxPrefixMexSum(int[] arr) {
        Set<Integer> present = new HashSet<>();
        for (int v : arr) present.add(v);
        long k = 0;
        while (present.contains((int) k)) k++;
        long n = arr.length;
        long climb = k * (k + 1) / 2; // slots 1 to k earn 1, 2, ..., k
        long flat = (n - k) * k; // every later slot earns k
        return climb + flat;
    }
}
