#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string kthLargestNumber(vector<string>& nums, int k) {
        // The answer is the largest value that at least k entries are greater than or equal to.
        const string* best = nullptr;
        for (const string& candidate : nums) {
            int atLeast = 0;
            for (const string& other : nums) {
                if (compare(other, candidate) >= 0) {
                    atLeast++;
                }
            }
            if (atLeast >= k && (best == nullptr || compare(candidate, *best) > 0)) {
                best = &candidate;
            }
        }
        return *best;
    }

private:
    // Above zero when a is the larger number, zero when they are equal, below zero when b is.
    static int compare(const string& a, const string& b) {
        if (a.size() != b.size()) {
            return a.size() > b.size() ? 1 : -1;
        }
        return a.compare(b);
    }
};
