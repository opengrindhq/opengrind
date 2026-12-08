class Solution {
public:
    char nodeGender(long long n, long long k) {
        bool flipped = false;
        for (long long level = n; level > 1; level--) {
            if (k % 2 == 0) flipped = !flipped;
            k = (k + 1) / 2;
        }
        return flipped ? 'F' : 'M';
    }
};
