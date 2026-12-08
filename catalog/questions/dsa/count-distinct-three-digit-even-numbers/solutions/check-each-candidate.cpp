#include <vector>
using namespace std;

class Solution {
public:
    int totalNumbers(vector<int>& digits) {
        int available[10] = {0};
        for (int d : digits) {
            available[d]++;
        }
        int count = 0;
        for (int number = 100; number < 1000; number += 2) {  // every even three-digit number
            int needed[10] = {0};
            needed[number / 100]++;
            needed[number / 10 % 10]++;
            needed[number % 10]++;
            bool fits = true;
            for (int d = 0; d < 10; d++) {
                if (needed[d] > available[d]) {
                    fits = false;
                }
            }
            if (fits) {
                count++;
            }
        }
        return count;
    }
};
