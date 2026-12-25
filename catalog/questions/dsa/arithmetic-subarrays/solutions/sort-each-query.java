class Solution {
    public boolean[] checkArithmeticSubarrays(int[] nums, int[] l, int[] r) {
        boolean[] answer = new boolean[l.length];
        for (int q = 0; q < l.length; q++) {
            int[] part = Arrays.copyOfRange(nums, l[q], r[q] + 1);
            Arrays.sort(part);
            int first = part[1] - part[0];
            boolean ok = true;
            for (int i = 0; i + 1 < part.length; i++) {
                int left = part[i], right = part[i + 1];
                int gap = right - left;
                if (gap != first) {
                    ok = false;
                    break;
                }
            }
            answer[q] = ok;
        }
        return answer;
    }
}
