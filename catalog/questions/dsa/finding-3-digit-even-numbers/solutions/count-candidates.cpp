#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findEvenNumbers(vector<int>& digits) {
        int supply[10] = {0};
        for (int d : digits) supply[d]++;
        vector<int> result;
        // Starting at 100 and stepping by 2 keeps the candidates even, with no leading zero, and in order.
        for (int number = 100; number < 1000; number += 2) {
            int need[10] = {0};
            need[number / 100]++;
            need[number / 10 % 10]++;
            need[number % 10]++;
            bool ok = true;
            for (int d = 0; d < 10; d++) {
                if (need[d] > supply[d]) ok = false;
            }
            if (ok) result.push_back(number);
        }
        return result;
    }
};
