class Solution {
public:
    int kthSpecial(int l, int r, int k) {
        int found = 0;
        for (int x = l; x <= r; x++) {
            if (containsPattern(x)) {
                found++;
                if (found == k) return x;
            }
        }
        return -1;
    }

private:
    // The three digits starting at place i spell 101 when the low three bits of x >> i equal 5.
    bool containsPattern(int x) {
        for (int i = 0; (x >> i) > 0; i++) {
            int window = (x >> i) & 7;
            if (window == 5) return true;
        }
        return false;
    }
};
