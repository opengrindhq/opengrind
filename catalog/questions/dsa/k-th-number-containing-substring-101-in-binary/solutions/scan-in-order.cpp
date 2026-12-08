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
    // Bits i, i+1, i+2 read 1, 0, 1 when the low three bits of x >> i equal 5.
    bool containsPattern(int x) {
        for (int i = 0; (x >> i) > 0; i++) {
            if (((x >> i) & 7) == 5) return true;
        }
        return false;
    }
};
