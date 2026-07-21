using System;
using System.Collections.Generic;
using System.Text;

namespace DiceRoller;
/// <summary>
/// Represents a die used in games or simulations,
/// with a configurable number of sides.
/// </summary>
/// <remarks>The <see cref="Die"/> classmodels a standard die, 
/// allowing the number of sides to be specified  This can be used for games,
/// random number generation, or other scenarios requiring dice rolls
/// </remarks>

public class Die
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Die"/> class 
    /// with the specified number of sides.
    /// </summary>
    /// <param name="numSides"></param>
    /// The number of sides for the die. Must be greater than zero.
    /// </param>
    /// <exception cref ="ArgumentOutOfRangeException"> Thrown when invalid number of sides is provided </exception>
    /// </exception>
    public Die(byte numSides) 
    { 
        if(numSides == 0 || numSides > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(numSides)
                , $"{nameof(numSides)} must be greater than 0 and less than or equal to 21");
        }
        NumberOfSides = numSides;
    }
    /// <summary>
    /// Gets the number of sides of the die.
    /// </summary>
    public byte NumberOfSides { get; private set; } 
}
    

