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
        long rest = total - lowest - highest;
        int count = salary.length - 2; // how many salaries are left
        double answer = (double) rest / count;
        return answer;
    }
}
