class Solution {
    public int maximumGroups(int[] grades) {
        long students = grades.length;
        long groups = 0;
        long needed = 1; // the fewest students that groups + 1 groups can use
        while (needed <= students) {
            groups++;
            needed += groups + 1;
        }
        return (int) groups;
    }
}
