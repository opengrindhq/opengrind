#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> chunkText(string text, int size, int overlap) {
        vector<string> chunks;
        if (text.empty()) return chunks;
        int step = size - overlap;
        int n = (int)text.size();
        int start = 0;
        while (true) {
            chunks.push_back(text.substr(start, size));
            if (start + size >= n) break;
            start += step;
        }
        return chunks;
    }
};
