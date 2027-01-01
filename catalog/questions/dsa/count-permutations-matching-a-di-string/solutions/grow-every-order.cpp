#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countDiPermutations(string s) {
        long long answer = grow(s, {0});
        return (int)answer;
    }

private:
    // How many full permutations grow out of this arrangement of the numbers 0 to placed - 1.
    long long grow(const string& s, const vector<int>& order) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        int placed = order.size();
        if (placed == n + 1) return 1;
        int last = order.back();
        char letter = s[placed - 1];
        // A rise ranks above the last number; a fall takes its rank or lower.
        int low = letter == 'I' ? last + 1 : 0;
        int high = letter == 'I' ? placed : last;
        long long total = 0;
        for (int rank = low; rank <= high; rank++) {
            // Make room: every number at this rank or higher moves up by one.
            vector<int> grown;
            for (int v : order) grown.push_back(v >= rank ? v + 1 : v);
            grown.push_back(rank);
            long long found = grow(s, grown);
            long long soFar = total + found;
            total = soFar;
        }
        return total % MOD;
    }
};
