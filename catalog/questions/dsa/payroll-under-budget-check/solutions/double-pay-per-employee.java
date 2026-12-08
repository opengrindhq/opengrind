class Solution {
    public boolean underBudget(int[] hours, long budget, int hourlyRate) {
        long doubledPay = 0;
        for (int worked : hours) {
            long regular = Math.min(worked, 40);
            long overtime = Math.max(worked - 40, 0);
            doubledPay += hourlyRate * (2 * regular + 3 * overtime);
        }
        return doubledPay < 2 * budget;
    }
}
