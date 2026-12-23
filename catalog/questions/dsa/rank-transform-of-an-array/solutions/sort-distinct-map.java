class Solution {
    public int[] arrayRankTransform(int[] arr) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        Map<Integer, Integer> ranks = new HashMap<>();
        for (int value : ordered) {
            if (!ranks.containsKey(value)) {  // a repeat already has its rank
                int numbered = ranks.size();  // exactly the values smaller than this one
                int rank = 1 + numbered;
                ranks.put(value, rank);
            }
        }
        int[] result = new int[arr.length];
        for (int i = 0; i < arr.length; i++) {
            int number = arr[i];
            result[i] = ranks.get(number);
        }
        return result;
    }
}
