class Solution {
    private static class Pair {
        final String trimmed;
        final int index;

        Pair(String trimmed, int index) {
            this.trimmed = trimmed;
            this.index = index;
        }
    }

    public int[] smallestTrimmedNumbers(String[] nums, int[][] queries) {
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int k = queries[q][0], trim = queries[q][1];
            Pair[] pairs = new Pair[nums.length];
            for (int i = 0; i < nums.length; i++) {
                pairs[i] = new Pair(nums[i].substring(nums[i].length() - trim), i);
            }
            // Strings of one length compare like the numbers they stand for; equal ones fall back to the index.
            Arrays.sort(pairs, (a, b) -> {
                int order = a.trimmed.compareTo(b.trimmed);
                return order != 0 ? order : Integer.compare(a.index, b.index);
            });
            int index = pairs[k - 1].index;
            answer[q] = index;
        }
        return answer;
    }
}
