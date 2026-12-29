#include <vector>
using namespace std;

class Solution {
public:
    int largestUnbuyablePrice(int first, int second) {
        vector<bool> can_make = {true};
        int price = 0;
        int in_a_row = 0;
        int answer = 0;
        while (in_a_row < first) {
            price++;
            int without_first = price - first;
            int without_second = price - second;
            bool from_first = without_first >= 0 && can_make[without_first];
            bool from_second = without_second >= 0 && can_make[without_second];
            can_make.push_back(from_first || from_second);
            if (can_make[price]) {
                in_a_row++;
            } else {
                in_a_row = 0;
                answer = price;
            }
        }
        return answer;
    }
};
