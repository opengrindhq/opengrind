#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // One destination for one piece: where it stands at each second 0 to 7, and how many steps it takes.
    struct Choice {
        int row[8];
        int col[8];
        int steps;
    };

    static vector<Choice> choicesFor(const string& piece, int r, int c) {
        vector<pair<int, int>> lines;
        if (piece == "rook" || piece == "queen") {
            lines.push_back(make_pair(1, 0));
            lines.push_back(make_pair(-1, 0));
            lines.push_back(make_pair(0, 1));
            lines.push_back(make_pair(0, -1));
        }
        if (piece == "bishop" || piece == "queen") {
            lines.push_back(make_pair(1, 1));
            lines.push_back(make_pair(1, -1));
            lines.push_back(make_pair(-1, 1));
            lines.push_back(make_pair(-1, -1));
        }
        vector<Choice> out;
        Choice stay;
        for (int t = 0; t < 8; t++) {
            stay.row[t] = r;
            stay.col[t] = c;
        }
        stay.steps = 0;
        out.push_back(stay);
        for (size_t d = 0; d < lines.size(); d++) {
            int dr = lines[d].first, dc = lines[d].second;
            for (int steps = 1; steps <= 7; steps++) {
                int nr = r + dr * steps, nc = c + dc * steps;
                if (nr < 1 || nr > 8 || nc < 1 || nc > 8) break;
                Choice ch;
                for (int t = 0; t < 8; t++) {
                    int k = t < steps ? t : steps;
                    ch.row[t] = r + dr * k;
                    ch.col[t] = c + dc * k;
                }
                ch.steps = steps;
                out.push_back(ch);
            }
        }
        return out;
    }

    static bool valid(const vector<const Choice*>& chosen) {
        int horizon = 0;
        for (const Choice* ch : chosen) {
            if (ch->steps > horizon) horizon = ch->steps;
        }
        // Every second up to the last arrival, the pieces must stand on different squares.
        for (int t = 1; t <= horizon; t++) {
            for (size_t i = 0; i < chosen.size(); i++) {
                for (size_t j = i + 1; j < chosen.size(); j++) {
                    if (chosen[i]->row[t] == chosen[j]->row[t] && chosen[i]->col[t] == chosen[j]->col[t]) {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    static int countFrom(const vector<vector<Choice>>& options, vector<const Choice*>& chosen, size_t i) {
        if (i == options.size()) {
            return valid(chosen) ? 1 : 0;
        }
        int total = 0;
        for (const Choice& ch : options[i]) {
            chosen.push_back(&ch);
            total += countFrom(options, chosen, i + 1);
            chosen.pop_back();
        }
        return total;
    }

public:
    int countCombinations(vector<string>& pieces, vector<vector<int>>& positions) {
        vector<vector<Choice>> options;
        for (size_t i = 0; i < pieces.size(); i++) {
            options.push_back(choicesFor(pieces[i], positions[i][0], positions[i][1]));
        }
        vector<const Choice*> chosen;
        return countFrom(options, chosen, 0);
    }
};
