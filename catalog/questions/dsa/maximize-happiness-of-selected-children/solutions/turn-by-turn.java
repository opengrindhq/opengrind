class Solution {
    public long maximumHappinessSum(int[] happiness, int k) {
        int[] values = happiness.clone();
        List<Integer> available = new ArrayList<>();
        for (int i = 0; i < values.length; i++) available.add(i);
        long total = 0;
        for (int turn = 0; turn < k; turn++) {
            int at = 0;
            for (int j = 1; j < available.size(); j++) {
                if (values[available.get(j)] > values[available.get(at)]) at = j;
            }
            int pick = available.remove(at);
            total += values[pick];
            for (int i : available) {
                if (values[i] > 0) values[i]--;
            }
        }
        return total;
    }
}
