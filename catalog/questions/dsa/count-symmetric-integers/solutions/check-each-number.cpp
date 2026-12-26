#include <string>

using namespace std;

class Solution {
public:
    int countSymmetricIntegers(int low, int high) {
        int count = 0;
        for (int num = low; num <= high; num++) {
            string s = to_string(num);
            int len = s.length();
            if (len % 2 == 0) {
                int half = len / 2;
                int firstSum = 0;
                int secondSum = 0;
                for (int i = 0; i < half; i++) {
                    firstSum += s[i] - '0';
                    secondSum += s[i + half] - '0';
                }
                if (firstSum == secondSum) {
                    count++;
                }
            }
        }
        return count;
    }
};
