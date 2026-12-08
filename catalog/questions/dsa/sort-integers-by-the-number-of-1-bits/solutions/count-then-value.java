class Solution {
    public int[] sortByBits(int[] arr) {
        Integer[] boxed = new Integer[arr.length];
        for (int i = 0; i < arr.length; i++) boxed[i] = arr[i];
        Arrays.sort(boxed, (a, b) -> {
            int ca = Integer.bitCount(a), cb = Integer.bitCount(b);
            if (ca != cb) return Integer.compare(ca, cb);
            return Integer.compare(a, b);
        });
        int[] result = new int[arr.length];
        for (int i = 0; i < arr.length; i++) result[i] = boxed[i];
        return result;
    }
}
