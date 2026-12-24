class Solution {
public:
    int findMaxForm(vector<string>& strs, int m, int n) {
        best = 0;
        search(strs, 0, m, n, 0);
        return best;
    }

private:
    int best = 0;

    void search(const vector<string>& strs, int i, int zerosLeft, int onesLeft, int count) {
        if (i == (int)strs.size()) {
            best = max(best, count);
            return;
        }
        // Leave this string out, or take it when it still fits both budgets.
        search(strs, i + 1, zerosLeft, onesLeft, count);
        const string& s = strs[i];
        int zeros = (int)std::count(s.begin(), s.end(), '0');
        int ones = (int)s.size() - zeros;
        if (zeros <= zerosLeft && ones <= onesLeft)
            search(strs, i + 1, zerosLeft - zeros, onesLeft - ones, count + 1);
    }
};
