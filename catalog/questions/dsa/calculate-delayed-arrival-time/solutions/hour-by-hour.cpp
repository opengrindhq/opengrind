class Solution {
public:
    int findDelayedArrivalTime(int arrivalTime, int delayedTime) {
        int hour = arrivalTime;
        for (int passed = 1; passed <= delayedTime; passed++) {
            hour++;
            if (hour == 24) {
                hour = 0;
            }
        }
        return hour;
    }
};
