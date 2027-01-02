class Solution {
    public long countCommittees(int men, int women) {
        int people = men + women;  // persons 0 to men - 1 are the men, the rest are the women
        long count = 0;
        for (int first = 0; first < people - 2; first++) {
            for (int second = first + 1; second < people - 1; second++) {
                for (int third = second + 1; third < people; third++) {
                    int pickedMen = (first < men ? 1 : 0) + (second < men ? 1 : 0) + (third < men ? 1 : 0);
                    int pickedWomen = 3 - pickedMen;
                    if (pickedMen > 0 && pickedWomen > 0) count++;
                }
            }
        }
        return count;
    }
}
