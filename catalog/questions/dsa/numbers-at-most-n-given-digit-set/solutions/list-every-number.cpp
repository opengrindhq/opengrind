#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int atMostNGivenDigitSet(vector<string>& digits, int n) {
        // Build numbers one digit at a time. A number above n can't become a smaller one by adding digits, so drop it.
        int count = 0;
        vector<string> frontier = digits;
        while (!frontier.empty()) {
            vector<string> tested;
            tested.swap(frontier);
            vector<string> passed;
            for (const string& s : tested) {
                if (stoll(s) <= n) passed.push_back(s);
            }
            count += (int)passed.size();
            for (const string& s : passed) {
                for (const string& d : digits) frontier.push_back(s + d);
            }
        }
        return count;
    }
};
