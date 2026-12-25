using namespace std;

class Solution {
public:
    int countDigits(int num) {
        int original = num;
        int count = 0;
        while (num > 0) {
            int digit = num % 10;
            int remainder = original % digit;
            if (remainder == 0) {
                count++;
            }
            num /= 10;
        }
        return count;
    }
};
