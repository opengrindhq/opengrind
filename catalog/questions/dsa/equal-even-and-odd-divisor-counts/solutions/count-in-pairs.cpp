#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> splitTeamsEqually(vector<int>& numbers) {
        vector<bool> result;
        for (int n : numbers) {
            vector<int> even;
            vector<int> odd;
            for (int low = 1; low <= n / low; low++) {
                int remainder = n % low;
                if (remainder == 0) {
                    int high = n / low;
                    // A square's root is its own partner, so it goes in once.
                    vector<int> pair = low == high ? vector<int>{low} : vector<int>{low, high};
                    for (int d : pair) {
                        if (d % 2 == 0) {
                            even.push_back(d);
                        } else {
                            odd.push_back(d);
                        }
                    }
                }
            }
            result.push_back(even.size() == odd.size());
        }
        return result;
    }
};
