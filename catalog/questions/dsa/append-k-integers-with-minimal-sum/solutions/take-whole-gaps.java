class Solution {
    public long minimalKSum(int[] nums, int k) {
        int[] values = Arrays.stream(nums).distinct().sorted().toArray();
        long total = 0, need = k;
        long last = 0; // the last listed value passed so far
        for (int x : values) {
            if (need == 0) break;
            // The gap before x holds the free numbers last + 1 up to x - 1.
            long take = Math.min(x - last - 1, need);
            if (take > 0) {
                // Lowest plus highest number appended, times how many, halved.
                long added = (2 * last + take + 1) * take / 2;
                total += added;
                need -= take;
            }
            last = x;
        }
        // Every number after the last value passed is free.
        long added = (2 * last + need + 1) * need / 2;
        total += added;
        long answer = total;
        return answer;
    }
}
