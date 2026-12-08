#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestMultipleOfThree(vector<int>& digits) {
        int count[10] = {0};
        int total = 0;
        for (int d : digits) {
            count[d]++;
            total += d;
        }
        int need = total % 3;
        // Dropping one digit keeps more digits, so try that first.
        if (need != 0 && !dropSmallest(count, need, 1) && !dropSmallest(count, 3 - need, 2)) {
            return "";
        }
        string kept;
        for (int d = 9; d >= 0; d--) {
            kept += string(count[d], (char)('0' + d));
        }
        if (kept.empty()) return "";
        return kept[0] == '0' ? "0" : kept;
    }

private:
    // Remove the `howMany` smallest digits whose remainder is `residue`. False if there are too few.
    bool dropSmallest(int count[], int residue, int howMany) {
        int available = 0;
        for (int d = residue; d <= 9; d += 3) available += count[d];
        if (available < howMany) return false;
        for (int d = residue; d <= 9 && howMany > 0; d += 3) {
            int take = min(count[d], howMany);
            count[d] -= take;
            howMany -= take;
        }
        return true;
    }
};
