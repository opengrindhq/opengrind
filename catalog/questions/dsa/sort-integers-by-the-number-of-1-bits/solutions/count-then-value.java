class Solution {
    public int[] sortByBits(int[] arr) {
        // A sort with its own order needs Integer objects, not ints.
        Integer[] ranked = new Integer[arr.length];
        for (int i = 0; i < arr.length; i++) ranked[i] = arr[i];
        Arrays.sort(ranked, (a, b) -> {
            int onesA = Integer.bitCount(a), onesB = Integer.bitCount(b);
            if (onesA != onesB) return Integer.compare(onesA, onesB);  // fewer 1 bits first
            return Integer.compare(a, b);  // on a tie, the smaller value first
        });
        int[] result = new int[arr.length];
        for (int i = 0; i < arr.length; i++) result[i] = ranked[i];
        return result;
    }
}
