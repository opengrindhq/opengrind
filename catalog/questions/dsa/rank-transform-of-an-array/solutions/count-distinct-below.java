class Solution {
    public int[] arrayRankTransform(int[] arr) {
        int[] result = new int[arr.length];
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            Set<Integer> below = new HashSet<>();  // the distinct values smaller than this one
            for (int other : arr) {
                if (other < value) below.add(other);
            }
            int rank = 1 + below.size();
            result[i] = rank;
        }
        return result;
    }
}
