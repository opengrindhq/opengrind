class Solution {
public:
    bool checkPowersOfThree(int n) {
        // Only powers no larger than n can be part of the sum.
        vector<int> powers;
        long long p = 1;
        while (p <= n) {
            powers.push_back((int)p);
            p *= 3;
        }
        // Try every set of them, smallest sets first.
        vector<int> chosen;
        for (int r = 0; r <= (int)powers.size(); r++) {
            if (trySets(powers, r, 0, chosen, n)) return true;
        }
        return false;
    }

private:
    // Adds r more powers to chosen, from position start on, in every possible way.
    bool trySets(const vector<int>& powers, int r, int start, vector<int>& chosen, int n) {
        if (r == 0) {
            int total = 0;
            for (int power : chosen) total += power;
            return total == n;
        }
        for (int i = start; i + r <= (int)powers.size(); i++) {
            chosen.push_back(powers[i]);
            if (trySets(powers, r - 1, i + 1, chosen, n)) return true;
            chosen.pop_back();
        }
        return false;
    }
};
