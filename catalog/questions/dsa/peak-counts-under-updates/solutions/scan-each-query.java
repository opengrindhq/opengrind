class Solution {
    public int[] countOfPeaks(int[] nums, int[][] queries) {
        int[] values = nums.clone();
        List<Integer> answer = new ArrayList<>();
        for (int[] query : queries) {
            int kind = query[0], a = query[1], b = query[2];
            if (kind == 1) {
                int count = 0;
                // Only indices strictly inside the range have both neighbours in it.
                for (int i = a + 1; i < b; i++) {
                    int before = values[i - 1], here = values[i], after = values[i + 1];
                    int found = before < here && here > after ? 1 : 0;
                    count += found;
                }
                answer.add(count);
            } else {
                values[a] = b;
            }
        }

        int[] result = new int[answer.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = answer.get(i);
        }
        return result;
    }
}
