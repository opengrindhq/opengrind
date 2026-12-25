#include <algorithm>
#include <climits>
#include <string>
using namespace std;

class Solution {
public:
    int minimumSum(int num) {
        string digits = to_string(num);
        string places = "0123";  // positions in digits, in the order they are used
        int best = INT_MAX;
        do {
            string order;
            for (char p : places) order += digits[p - '0'];
            for (int cut = 1; cut <= 3; cut++) {
                // The digits before the cut make one number, and the rest make the other.
                int new1 = stoi(order.substr(0, cut));
                int new2 = stoi(order.substr(cut));
                int total = new1 + new2;
                best = min(best, total);
            }
        } while (next_permutation(places.begin(), places.end()));
        return best;
    }
};
