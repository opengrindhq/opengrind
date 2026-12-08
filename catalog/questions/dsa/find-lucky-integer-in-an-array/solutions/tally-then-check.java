class Solution {
    public int findLucky(int[] arr) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : arr) freq.merge(x, 1, Integer::sum);
        int best = -1;
        for (Map.Entry<Integer, Integer> e : freq.entrySet()) {
            int value = e.getKey();
            if (value == e.getValue() && value > best) best = value;
        }
        return best;
    }
}
