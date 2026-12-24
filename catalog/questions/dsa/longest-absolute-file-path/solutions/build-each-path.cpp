#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthLongestPath(string listing) {
        int best = 0;
        vector<string> names;
        size_t start = 0;
        while (true) {
            size_t end = listing.find('\n', start);
            bool last = end == string::npos;
            if (last) end = listing.size();
            string line = listing.substr(start, end - start);
            size_t depth = 0;
            while (depth < line.size() && line[depth] == '\t') depth++;
            string name = line.substr(depth);
            names.resize(depth);
            names.push_back(name);
            string path = names[0];   // the whole path, written out again
            for (size_t i = 1; i < names.size(); i++) path += "/" + names[i];
            if (name.find('.') != string::npos) best = max(best, (int)path.size());
            if (last) break;
            start = end + 1;
        }
        return best;
    }
};
