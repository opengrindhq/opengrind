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
            // Take words while the next one, and the space before it, still fit.
            int end = i + 1;
            int length = words[i].size();
            while (end < n) {
                int need = length + 1 + (int)words[end].size();
                if (need > maxWidth) {
                    break;
                }
                length = need;
                end++;
            }
            int gaps = end - i - 1;
            if (end == n || gaps == 0) {
                string text = words[i];
                for (int k = i + 1; k < end; k++) {
                    text += " ";
                    text += words[k];
                }
                text += string(maxWidth - (int)text.size(), ' ');
                lines.push_back(text);
            } else {
                int letters = 0;
                for (int k = i; k < end; k++) {
                    letters += (int)words[k].size();
                }
                int spare = maxWidth - letters;
                int each = spare / gaps;
                int extra = spare % gaps;
                string line = words[i];
                for (int k = 0; k < gaps; k++) {
                    // The first `extra` gaps, counting from the left, take one more space.
                    int bonus = k < extra ? 1 : 0;
                    int spaces = each + bonus;
                    line += string(spaces, ' ');
                    line += words[i + k + 1];
                }
                lines.push_back(line);
            }
            i = end;
        }
        return lines;
    }
};
