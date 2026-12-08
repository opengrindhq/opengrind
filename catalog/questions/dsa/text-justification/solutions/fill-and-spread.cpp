#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fullJustify(vector<string>& words, int maxWidth) {
        vector<string> lines;
        int n = words.size();
        int i = 0;
        while (i < n) {
            int end = i + 1;
            int length = words[i].size();
            while (end < n && length + 1 + (int)words[end].size() <= maxWidth) {
                length += 1 + (int)words[end].size();
                end++;
            }
            if (end == n || end - i == 1) {
                string text;
                for (int k = i; k < end; k++) {
                    if (k > i) {
                        text += " ";
                    }
                    text += words[k];
                }
                text += string(maxWidth - (int)text.size(), ' ');
                lines.push_back(text);
            } else {
                int gaps = end - i - 1;
                int letters = 0;
                for (int k = i; k < end; k++) {
                    letters += (int)words[k].size();
                }
                int spare = maxWidth - letters;
                int each = spare / gaps;
                int extra = spare % gaps;
                string line;
                for (int k = i; k < end - 1; k++) {
                    line += words[k];
                    line += string(each + (k - i < extra ? 1 : 0), ' ');
                }
                line += words[end - 1];
                lines.push_back(line);
            }
            i = end;
        }
        return lines;
    }
};
