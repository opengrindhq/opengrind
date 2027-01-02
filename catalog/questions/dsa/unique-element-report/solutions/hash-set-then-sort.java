class Solution {
    public int[] distinctReport(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            seen.add(x); // a repeat changes nothing
        }
        int count = seen.size();
        int[] distinct = new int[count];
        int i = 0;
        for (int x : seen) {
            distinct[i++] = x;
        }
        Arrays.sort(distinct);
        int[] report = new int[count + 1];
        report[0] = count;
        System.arraycopy(distinct, 0, report, 1, count);
        return report;
    }
}
