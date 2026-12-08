#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthLongestPath(string listing) {
        int best = 0;
        vector<int> lengths;   // lengths[d] is the path length of the latest directory at depth d
        size_t start = 0;
        while (true) {
            size_t end = listing.find('\n', start);
            bool last = end == string::npos;
            if (last) end = listing.size();
            string line = listing.substr(start, end - start);
            size_t depth = 0;
            while (depth < line.size() && line[depth] == '\t') depth++;
            string name = line.substr(depth);
            lengths.resize(depth);
            int length = (depth > 0 ? lengths[depth - 1] + 1 : 0) + (int)name.size();
            if (name.find('.') != string::npos) best = max(best, length);
            else lengths.push_back(length);
            if (last) break;
            start = end + 1;
        }
        return best;
    }
};
