class Solution {
public:
    int countDigitTimes(int low, int high, int digit, int times) {
        int count = 0;
        for (long long n = low; n <= high; n++) {
            // Read n's digits from the last one, and count the copies of digit.
            int copies = 0;
            long long rest = n;
            while (rest > 0) {
                if (rest % 10 == digit) copies++;
                rest /= 10;
            }
            if (copies == times) count++;
        }
        return count;
    }
};
