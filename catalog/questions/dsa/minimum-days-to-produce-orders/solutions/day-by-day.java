class Solution {
    public long minDays(int[] times, long orders) {
        // Try every day in turn, counting the items finished by then.
        long day = 0;
        while (true) {
            day++;
            long made = 0;
            for (int t : times) made += day / t;  // whole items this machine has finished
            if (made >= orders) return day;
        }
    }
}
