class Solution {
    public int countDays(int days, int[][] meetings) {
        Set<Integer> covered = new HashSet<>();
        for (int[] meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            for (int day = start; day <= end; day++) {
                covered.add(day);
            }
        }
        return days - covered.size();
    }
}
