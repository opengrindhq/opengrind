#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> chunkText(string text, int size, int overlap) {
        vector<string> chunks;
        if (text.empty()) return chunks;
        int n = (int)text.size();
        int step = size - overlap;
        int start = 0;
        while (true) {
            int end = start + size;
            string chunk = text.substr(start, size); // stops at the end of the text by itself
            chunks.push_back(chunk);
            if (end >= n) break; // every character is in a chunk now
            start += step;
        }
        return chunks;
    }
};
