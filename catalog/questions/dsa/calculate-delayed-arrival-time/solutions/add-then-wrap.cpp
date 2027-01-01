class Solution {
public:
    int findDelayedArrivalTime(int arrivalTime, int delayedTime) {
        int total = arrivalTime + delayedTime;
        int hour = total % 24;
        return hour;
    }
};
