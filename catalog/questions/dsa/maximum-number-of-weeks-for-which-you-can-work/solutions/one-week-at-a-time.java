class Solution {
    public long numberOfWeeks(int[] milestones) {
        int[] left = milestones.clone();
        int last = -1;
        long weeks = 0;
        while (true) {
            // Among the projects not worked on last week, pick the one with the most milestones left.
            int pick = -1;
            for (int i = 0; i < left.length; i++) {
                if (i != last && left[i] > 0 && (pick < 0 || left[i] > left[pick])) pick = i;
            }
            if (pick < 0) break;
            left[pick]--;
            last = pick;
            weeks++;
        }
        return weeks;
    }
}
