#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestBaseSegment(int segmentSize, string missingData) {
        vector<int> counts(26, 0);
        for (char ch : missingData) counts[ch - 'a']++;
        int letters = 0;
        for (int c : counts) if (c > 0) letters++;
        if (letters > segmentSize) return "-1";

        int copies = 0;
        int total = segmentSize + 1;
        string must;
        while (total > segmentSize) {
            copies++;
            must.clear();
            for (int i = 0; i < 26; i++) {
                // What one copy must hold: the count split over the copies, rounded up.
                int share = (counts[i] + copies - 1) / copies;
                must.append(share, (char)('a' + i));
            }
            total = (int)must.size();
        }
        return string(segmentSize - total, 'a') + must;
    }
};
