/**
 * @param {number[][]} image
 * @param {number} threshold
 * @return {number[][]}
 */
function regionAverages(image, threshold) {
    const m = image.length, n = image[0].length;
    // totals[r][c] adds up the levels of the smooth patches over a pixel, and counts[r][c] says how many there are.
    const totals = Array.from({length: m}, () => new Array(n).fill(0));
    const counts = Array.from({length: m}, () => new Array(n).fill(0));
    for (let i = 0; i + 2 < m; i++) {
        for (let j = 0; j + 2 < n; j++) {
            const smooth = isSmooth(image, threshold, i, j);
            if (!smooth) continue;
            let total = 0;
            for (let r = i; r < i + 3; r++) {
                for (let c = j; c < j + 3; c++) total += image[r][c];
            }
            const level = Math.floor(total / 9);
            for (let r = i; r < i + 3; r++) {
                for (let c = j; c < j + 3; c++) {
                    totals[r][c] += level;
                    counts[r][c] += 1;
                }
            }
        }
    }
    // A pixel in no smooth patch has a count of 0 and keeps its own intensity.
    const result = Array.from({length: m}, () => new Array(n).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            result[r][c] = counts[r][c] > 0 ? Math.floor(totals[r][c] / counts[r][c]) : image[r][c];
        }
    }
    return result;
}

// Compares all twelve neighbouring pairs of the patch whose top-left pixel is (i, j).
function isSmooth(image, threshold, i, j) {
    for (let r = i; r < i + 3; r++) {
        for (let c = j; c < j + 3; c++) {
            if (c + 1 < j + 3 && Math.abs(image[r][c] - image[r][c + 1]) > threshold) return false;
            if (r + 1 < i + 3 && Math.abs(image[r][c] - image[r + 1][c]) > threshold) return false;
        }
    }
    return true;
}
