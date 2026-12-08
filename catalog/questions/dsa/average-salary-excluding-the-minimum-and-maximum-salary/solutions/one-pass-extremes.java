class Solution {
    public double average(int[] salary) {
        long total = 0;
        int lowest = salary[0];
        int highest = salary[0];
        for (int value : salary) {
            total += value;
            lowest = Math.min(lowest, value);
            highest = Math.max(highest, value);
        }
        return (double) (total - lowest - highest) / (salary.length - 2);
    }
}
