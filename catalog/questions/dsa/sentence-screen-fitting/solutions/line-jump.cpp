#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSentenceFits(vector<string>& sentence, int rows, int cols) {
        int n = sentence.size();
        for (const string& word : sentence) {
            if ((int)word.size() > cols) return 0;
        }
        // For a line that starts with each word: the word the next line starts with, and copies finished on it.
        vector<int> nextStart(n, 0), finished(n, 0);
        for (int start = 0; start < n; start++) {
            int room = cols;
            int word = start;
            bool first = true;
            while (true) {
                int need = (int)sentence[word].size() + (first ? 0 : 1);
                if (need > room) break;
                room -= need;
                first = false;
                if (word == n - 1) finished[start]++;
                word = (word + 1) % n;
            }
            nextStart[start] = word;
        }
        long long copies = 0;
        int word = 0;
        for (int r = 0; r < rows; r++) {
            copies += finished[word];
            word = nextStart[word];
        }
        return (int)copies;
    }
};
