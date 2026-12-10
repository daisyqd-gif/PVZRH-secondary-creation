namespace CustomPlantClass.Main
{
    /// <summary>
    /// Helpers for IEnumerables and lists
    /// </summary>
    public static class ListHelper
    {
        /// <summary>
        /// Returns a list containing the original fusion pair and its mirrored version.
        /// </summary>
        public static List<(ID, ID)> MirrorTuple((ID, ID) input)
        {
            return new List<(ID, ID)>
            {
                (input.Item1, input.Item2),
                (input.Item2, input.Item1)
            };
        }

        /// <summary>
        /// Flattens an array of fusion lists into a single list.
        /// </summary>
        public static List<(ID, ID)> FlattenFusionArray(List<(ID, ID)>[] input)
        {
            var result = new List<(ID, ID)>();
            if (input == null) return result;

            foreach (var sublist in input)
            {
                if (sublist == null) continue;
                foreach (var pair in sublist)
                    result.Add(pair);
            }
            return result;
        }

        /// <summary>
        /// Mirrors every fusion pair in a list.
        /// </summary>
        public static List<(ID, ID)> MirrorList(List<(ID, ID)> input)
        {
            var result = new List<(ID, ID)>();
            if (input == null) return result;

            foreach (var pair in input)
            {
                result.Add((pair.Item1, pair.Item2));
                result.Add((pair.Item2, pair.Item1));
            }
            return result;
        }

        /// <summary>
        /// Removes duplicate fusion pairs.
        /// </summary>
        public static List<(ID, ID)> DeduplicateFusions(List<(ID, ID)> input)
        {
            var set = new HashSet<(int, int)>();
            var result = new List<(ID, ID)>();

            foreach (var pair in input)
            {
                var key = ((int)pair.Item1, (int)pair.Item2);
                if (set.Add(key))
                    result.Add(pair);
            }
            return result;
        }

        /// <summary>
        /// Creates a mirrored fusion list from simple pair definitions.
        /// </summary>
        public static List<(ID, ID)> Fusion(params (ID, ID)[] pairs)
        {
            var result = new List<(ID, ID)>();
            foreach (var p in pairs)
            {
                result.Add((p.Item1, p.Item2));
                result.Add((p.Item2, p.Item1));
            }
            return result;
        }
    }
}