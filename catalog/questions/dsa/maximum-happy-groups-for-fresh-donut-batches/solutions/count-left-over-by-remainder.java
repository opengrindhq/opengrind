class Solution {
    private int b;
    private int[] left;
    private HashMap<Long, Integer> memo;

    public int maxHappyGroups(int batchSize, int[] groups) {
        b = batchSize;
        left = new int[b];
        for (int g : groups) left[g % b]++;
        int happy = left[0];
        left[0] = 0;
        memo = new HashMap<>();
        return happy + best(0);
    }

    private int best(int served) {
        long key = 0;
        for (int s = 0; s < b; s++) key = key * 31 + left[s];
        Integer cached = memo.get(key);
        if (cached != null) return cached;
        int result = 0;
        for (int size = 1; size < b; size++) {
            if (left[size] > 0) {
                left[size]--;
                int gain = served == 0 ? 1 : 0;
                result = Math.max(result, gain + best((served + size) % b));
                left[size]++;
            }
        }
        memo.put(key, result);
        return result;
    }
}
