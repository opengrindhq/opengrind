class Solution {
    private int minutes(String time) {
        int hour = Integer.parseInt(time.substring(0, 2)), minute = Integer.parseInt(time.substring(3, 5));
        int count = hour * 60 + minute;
        return count;
    }

    public boolean haveConflict(String[] event1, String[] event2) {
        int start1 = minutes(event1[0]), end1 = minutes(event1[1]);
        int start2 = minutes(event2[0]), end2 = minutes(event2[1]);
        // The second event may lie wholly before the first, or wholly after it. Meeting at one moment is a clash, so equal times pass.
        boolean notBefore = start1 <= end2;
        boolean notAfter = start2 <= end1;
        return notBefore && notAfter;
    }
}
