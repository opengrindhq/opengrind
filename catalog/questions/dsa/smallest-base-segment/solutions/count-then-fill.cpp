#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestBaseSegment(int segmentSize, string missingData) {
        vector<int> counts(26, 0);
        for (char ch : missingData) counts[ch - 'a']++;
        int distinct = 0;
        for (int c : counts) if (c > 0) distinct++;
        if (distinct > segmentSize) return "-1";
        int lo = 1, hi = (int)missingData.size();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long long total = 0;
            for (int c : counts) {
                int share = (c + mid - 1) / mid;
                total += share;
            }
            if (total <= segmentSize) hi = mid; else lo = mid + 1;
        }
        vector<int> need(26);
        long long spare = segmentSize;
        for (int i = 0; i < 26; i++) {
            need[i] = (counts[i] + lo - 1) / lo;
            spare -= need[i];
        }
        string out;
        for (int pos = 0; pos < segmentSize; pos++) {
            char letter = 'a';
            if (spare > 0 || need[0] > 0) {
                if (need[0] > 0) need[0]--; else spare--;
            } else {
                int i = 0;
                while (need[i] == 0) i++;
                letter = (char)('a' + i);
                need[i]--;
            }
            out += letter;
        }
        return out;
    }
};
