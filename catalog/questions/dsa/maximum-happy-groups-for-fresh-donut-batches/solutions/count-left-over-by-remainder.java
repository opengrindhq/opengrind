class Solution {
    private int b;
    private HashMap<Long, Integer> memo;

    public int maxHappyGroups(int batchSize, int[] groups) {
        b = batchSize;
        int[] left = new int[b];
        for (int g : groups) {
            int over = g % b;
            left[over]++;
        }
        // Groups that fill whole batches are happy when served first, and they leave the next batch fresh.
        int happy = left[0];
        left[0] = 0;
        memo = new HashMap<>();
        int answer = happy + best(left, 0);
        return answer;
    }

    private int best(int[] left, int served) {
        // The counts alone fix `served`, so they are a complete key.
        long key = 0;
        for (int s = 0; s < b; s++) key = key * 31 + left[s];
        Integer cached = memo.get(key);
        if (cached != null) return cached;
        int result = 0;
        for (int size = 1; size < b; size++) {
            if (left[size] > 0) {
                int[] rest = left.clone();
                rest[size]--;
                int gain = served == 0 ? 1 : 0;
                int after = (served + size) % b;
                int ahead = best(rest, after);
                int total = gain + ahead;
                result = Math.max(result, total);
            }
        }
        memo.put(key, result);
        return result;
    }
}
